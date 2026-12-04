namespace CozinhaDigital.API {
    public class WeatherForecast {
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public int TemperatureC { get; set; }
        public int TemperatureF => TemperatureC * 2 - 32;
        public string Summary { get; set; } = "Sample Weather Data";
    }
}