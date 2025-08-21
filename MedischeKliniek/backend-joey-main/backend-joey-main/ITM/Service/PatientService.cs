using ITM.Dtos;
using ITM.Helpers;
using ITM.Interfaces;
using ITM.Mappers;

namespace ITM.Service
{
    public class PatientService
    {
        private readonly IPatientRepository _pantientRepository;

        public PatientService(IPatientRepository pantientRepository)
        {
            _pantientRepository = pantientRepository;
        }
        public async Task<IEnumerable<PrescriptionDto>> GetPrescription(int BSN, QueryObject queryObject)
        {
            var prescriptionsPatient = await _pantientRepository.FindByIdAsync(BSN, queryObject);
            var prescriptionDto = prescriptionsPatient.Items.Select(p => p?.ToPrescriptionDto());
            return prescriptionDto;
        }
    }
}