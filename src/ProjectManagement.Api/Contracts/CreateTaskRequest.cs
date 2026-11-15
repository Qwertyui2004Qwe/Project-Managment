namespace ProjectManagement.Api.Contracts
{
    public record CreateTaskRequest(int Id, int ProjectId, string Title);
}
