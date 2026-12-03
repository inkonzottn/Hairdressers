using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Hairdressers
{
    public class ScheduleRepository
    {
        private const string UpsertSql = @"
            IF EXISTS (SELECT 1 FROM MasterSchedules WHERE masterId = @mId AND workDate = @d)
                UPDATE MasterSchedules SET startTime = @st, endTime = @et, isWorking = @w
                WHERE masterId = @mId AND workDate = @d
            ELSE
                INSERT INTO MasterSchedules (masterId, workDate, startTime, endTime, isWorking)
                VALUES (@mId, @d, @st, @et, @w)";

        // null, якщо графік на цей день не заданий
        public DaySchedule GetDay(int masterId, DateTime date)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT startTime, endTime, isWorking FROM MasterSchedules WHERE masterId = @mId AND workDate = @d", conn))
            {
                cmd.Parameters.AddWithValue("@mId", masterId);
                cmd.Parameters.AddWithValue("@d", date.Date);
                conn.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new DaySchedule
                    {
                        IsWorking = Convert.ToBoolean(r["isWorking"]),
                        Start = r["startTime"] as TimeSpan?,
                        End = r["endTime"] as TimeSpan?
                    };
                }
            }
        }

        public DataTable GetAppointments(int masterId, DateTime date)
        {
            string query = @"SELECT a.id AS [id], a.date AS [Час], c.firstName + ' ' + c.lastName AS [Клієнт], s.title AS [Послуга]
                             FROM Appointments a
                             INNER JOIN Clients c ON a.clientId = c.id
                             INNER JOIN Services s ON a.serviceId = s.id
                             WHERE a.masterId = @mId AND CAST(a.date AS DATE) = @d AND a.status <> N'Скасовано'
                             ORDER BY a.date";

            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@mId", masterId);
                adapter.SelectCommand.Parameters.AddWithValue("@d", date.Date);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public void SaveDay(int masterId, DateTime date, DaySchedule s)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();
                Upsert(conn, null, masterId, date, s);
            }
        }

        // Пн–Пт 9:00–18:00, Сб–Нд вихідні; усе в одній транзакції
        public void GenerateMonth(int masterId, int year, int month)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        for (int day = 1; day <= DateTime.DaysInMonth(year, month); day++)
                        {
                            DateTime d = new DateTime(year, month, day);
                            bool weekend = d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday;

                            Upsert(conn, trans, masterId, d, new DaySchedule
                            {
                                IsWorking = !weekend,
                                Start = weekend ? (TimeSpan?)null : new TimeSpan(9, 0, 0),
                                End = weekend ? (TimeSpan?)null : new TimeSpan(18, 0, 0)
                            });
                        }
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // кількість записів по днях місяця для графіка
        public int[] GetMonthCounts(int masterId, int year, int month)
        {
            int[] counts = new int[DateTime.DaysInMonth(year, month)];

            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT DAY(date) FROM Appointments as a WHERE masterId = @mId AND YEAR(date) = @y AND MONTH(date) = @m AND a.status <> N'Скасовано'", conn))
            {
                cmd.Parameters.AddWithValue("@mId", masterId);
                cmd.Parameters.AddWithValue("@y", year);
                cmd.Parameters.AddWithValue("@m", month);
                conn.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) counts[r.GetInt32(0) - 1]++;
            }
            return counts;
        }

        private void Upsert(SqlConnection conn, SqlTransaction trans, int masterId, DateTime date, DaySchedule s)
        {
            using (SqlCommand cmd = new SqlCommand(UpsertSql, conn, trans))
            {
                cmd.Parameters.AddWithValue("@mId", masterId);
                cmd.Parameters.AddWithValue("@d", date.Date);
                cmd.Parameters.AddWithValue("@st", (object)s.Start ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@et", (object)s.End ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@w", s.IsWorking);
                cmd.ExecuteNonQuery();
            }
        }

        public List<BoardMaster> GetBoard(DateTime date)
        {
            List<BoardMaster> list = new List<BoardMaster>();

            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();

                string mq = @"SELECT m.id, m.firstName, m.lastName, m.specialization, s.isWorking, s.startTime, s.endTime
                      FROM Masters m
                      LEFT JOIN MasterSchedules s ON s.masterId = m.id AND s.workDate = @d
                      ORDER BY m.firstName, m.lastName";
                using (SqlCommand cmd = new SqlCommand(mq, conn))
                {
                    cmd.Parameters.AddWithValue("@d", date.Date);
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new BoardMaster
                            {
                                Id = Convert.ToInt32(r["id"]),
                                Name = r["firstName"] + " " + r["lastName"],
                                Spec = r["specialization"] as string ?? "",
                                HasSchedule = r["isWorking"] != DBNull.Value,
                                IsWorking = r["isWorking"] != DBNull.Value && Convert.ToBoolean(r["isWorking"]),
                                Start = r["startTime"] as TimeSpan?,
                                End = r["endTime"] as TimeSpan?
                            });
                }

                string aq = @"SELECT a.id, a.masterId, a.date, a.status, c.firstName + ' ' + c.lastName AS client,
                             s.title, s.durationMinutes
                      FROM Appointments a
                      INNER JOIN Clients c ON a.clientId = c.id
                      INNER JOIN Services s ON a.serviceId = s.id
                      WHERE CAST(a.date AS DATE) = @d
                      ORDER BY a.date";
                using (SqlCommand cmd = new SqlCommand(aq, conn))
                {
                    cmd.Parameters.AddWithValue("@d", date.Date);
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            int mId = Convert.ToInt32(r["masterId"]);
                            BoardMaster m = list.Find(x => x.Id == mId);
                            if (m == null) continue;
                            m.Appointments.Add(new BoardAppointment
                            {
                                Id = Convert.ToInt32(r["id"]),
                                Start = Convert.ToDateTime(r["date"]).TimeOfDay,
                                Minutes = Convert.ToInt32(r["durationMinutes"]),
                                Client = r["client"].ToString(),
                                Service = r["title"].ToString(),
                                Status = r["status"].ToString()
                            });
                        }
                }
            }
            return list;
        }
    }
}