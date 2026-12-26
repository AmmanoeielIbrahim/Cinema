namespace Cinema.ServicesAbstraction.Abstractions.Email
{
    public interface IEmailTemplateService
    {
        Task<string> RenderAsync<TModel>(string templateName, TModel model, CancellationToken cancellationToken = default);
    }
}