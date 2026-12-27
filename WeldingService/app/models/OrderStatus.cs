namespace WeldingService.Models;

public enum OrderStatus
{
    New = 0, Consultation = 10, Measurement = 20, Sketch = 30,
    Scheduled = 40, Manufacturing = 50, Painting = 60,
    Installation = 70, Completed = 80, Cancelled = 90
}