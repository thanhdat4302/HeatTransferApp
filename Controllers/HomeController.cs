using Microsoft.AspNetCore.Mvc;
using HeatTransferApp.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace HeatTransferApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new CalculationParams());
        }

        [HttpPost]
        public IActionResult Calculate([FromBody] CalculationParams p)
        {
            try
            {
                var results = new List<ResultPoint>();

                if (p.D <= 0 || p.Wz <= 0 || p.Cz <= 0 || p.Gm <= 0 || p.Cm <= 0 || p.Av <= 0)
                {
                    return BadRequest("Входные данные должны быть больше нуля.");
                }

                double S = Math.PI * Math.Pow(p.D, 2) / 4;
                double m = (p.Gm * p.Cm) / (p.Wz * S * p.Cz);
                double Y0 = (p.Av * p.H0) / (p.Wz * p.Cz * 1000);

                double exponent1 = -(1 - m) * Y0 / m;
                if (exponent1 < -700) exponent1 = -700;

                double expVal = Math.Exp(exponent1);
                double denom = 1 - m * expVal;

                if (Math.Abs(denom) < 1e-10) denom = 1e-10;

                double step = 0.5;

                for (double y = 0; y <= p.H0 + 0.001; y += step)
                {
                    double Y = (p.Av * y) / (p.Wz * p.Cz * 1000);

                    double exponent2 = -(1 - m) * Y / m;
                    if (exponent2 < -700) exponent2 = -700;

                    double expTerm = Math.Exp(exponent2);

                    double teta = 1 - expTerm;
                    double nu = 1 - m * expTerm;

                    double tetaNorm = teta / denom;
                    double nuNorm = nu / denom;

                    double t = p.TMat + (p.TGas - p.TMat) * tetaNorm;
                    double T = p.TMat + (p.TGas - p.TMat) * nuNorm;

                    results.Add(new ResultPoint
                    {
                        Height_y = y,
                        Relative_Y = Y,
                        TempMat = Math.Round(t, 2),
                        TempGas = Math.Round(T, 2),
                        Diff = Math.Round(Math.Abs(t - T), 2)
                    });
                }

                return Json(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "LỖI C#: " + ex.Message);
            }
        }

        // Hàm lưu phương án
        [HttpPost]
        public IActionResult SaveCalculation([FromBody] CalculationParams p)
        {
            try
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "saved_calculations.json");
                string jsonString = System.Text.Json.JsonSerializer.Serialize(p);
                System.IO.File.AppendAllText(filePath, jsonString + Environment.NewLine);
                return Ok("Успешно сохранено!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}  