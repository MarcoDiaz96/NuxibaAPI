using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuxibaAPI.Data;
using NuxibaAPI.Models;
using System.Text;

namespace NuxibaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly NuxibaContext _db;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(NuxibaContext db, ILogger<ReportsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // GET: api/reports/workhours/csv
        // Opcional: ?from=2023-01-01&to=2023-12-31 para filtrar el rango de fechas
        [HttpGet("workhours/csv")]
        public async Task<IActionResult> GetWorkHoursCsv([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            // 1) Cargar datos necesarios
            var users = await _db.Users.AsNoTracking().ToListAsync();
            var areas = await _db.Areas.AsNoTracking().ToDictionaryAsync(a => a.IDArea, a => a.AreaName);

            // Cargar logins, opcionalmente por rango de fechas
            var loginsQuery = _db.Logins.AsNoTracking().OrderBy(l => l.User_id).ThenBy(l => l.Fecha).AsQueryable();
            if (from.HasValue) loginsQuery = loginsQuery.Where(l => l.Fecha >= from.Value);
            if (to.HasValue) loginsQuery = loginsQuery.Where(l => l.Fecha <= to.Value);

            var logins = await loginsQuery.ToListAsync();

            // 2) Agrupar y emparejar login->logout por usuario
            var rows = new List<(string Username, string FullName, string AreaName, double TotalHours, string TotalTimeFormatted)>();

            foreach (var user in users)
            {
                var userLogs = logins.Where(l => l.User_id == user.User_id).OrderBy(l => l.Fecha).ToList();
                if (userLogs.Count == 0)
                {
                    rows.Add((user.Login, $"{user.Nombres} {user.ApellidoPaterno} {user.ApellidoMaterno}".Trim(),
                        areas.GetValueOrDefault(user.IDArea, ""), 0.0, "0 segundos"));
                    continue;
                }

                long totalSeconds = 0;
                var usedLogout = new bool[userLogs.Count];

                // para cada login, buscar el primer logout posterior no usado
                for (int i = 0; i < userLogs.Count; i++)
                {
                    var entry = userLogs[i];
                    if (entry.TipoMov != 1) continue; // buscamos sólo logins

                    // buscar logout posterior no usado
                    for (int j = i + 1; j < userLogs.Count; j++)
                    {
                        if (usedLogout[j]) continue;
                        if (userLogs[j].TipoMov == 0 && userLogs[j].Fecha > entry.Fecha)
                        {
                            totalSeconds += (long)(userLogs[j].Fecha - entry.Fecha).TotalSeconds;
                            usedLogout[j] = true;
                            break;
                        }
                    }
                }

                var totalHours = Math.Round(totalSeconds / 3600.0, 2);
                var formatted = FormatSeconds(totalSeconds);

                rows.Add((user.Login,
                          $"{user.Nombres} {user.ApellidoPaterno} {user.ApellidoMaterno}".Trim(),
                          areas.GetValueOrDefault(user.IDArea, ""),
                          totalHours,
                          formatted));
            }

            // 3) Generar CSV
            var sb = new StringBuilder();
            sb.AppendLine("Username,FullName,Area,TotalHours,TotalTime");

            foreach (var r in rows)
            {
                sb.AppendLine($"{EscapeCsv(r.Username)},{EscapeCsv(r.FullName)},{EscapeCsv(r.AreaName)},{r.TotalHours},{EscapeCsv(r.TotalTimeFormatted)}");
            }

            var csvBytes = Encoding.UTF8.GetBytes(sb.ToString());
            var filename = $"workhours_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";

            return File(csvBytes, "text/csv; charset=utf-8", filename);
        }

        private static string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        private static string FormatSeconds(long totalSeconds)
        {
            var days = totalSeconds / 86400;
            var hours = (totalSeconds % 86400) / 3600;
            var minutes = (totalSeconds % 3600) / 60;
            var seconds = totalSeconds % 60;
            if (days > 0)
                return $"{days} días, {hours} horas, {minutes} minutos, {seconds} segundos";
            if (hours > 0)
                return $"{hours} horas, {minutes} minutos, {seconds} segundos";
            if (minutes > 0)
                return $"{minutes} minutos, {seconds} segundos";
            return $"{seconds} segundos";
        }
    }
}
