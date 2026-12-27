namespace UniversityManagementSystem.Model.Responses
{
    public class ResponseModel<TResponseModel>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public TResponseModel? Data { get; set; }
    }
}
