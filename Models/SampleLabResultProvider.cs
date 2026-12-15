namespace OOP_Four_Pillars.Models
{
    public class SampleLabResultProvider : ILabResultProvider
    {
        public string GetLabResult(string patientId)
        {
            if(patientId == "P-101")
            {
                return "John Doe | Blood type: O Positive";
            }

            return "No lab result found";
        }
    }
}
