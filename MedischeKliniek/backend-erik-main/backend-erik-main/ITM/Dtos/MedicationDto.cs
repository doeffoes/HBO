namespace ITM.Dtos
{
    public class MedicationDto
    {
        public string Name { get; set; } = string.Empty;
        public string ScientificName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public int Amount { get; set; }

    }
}