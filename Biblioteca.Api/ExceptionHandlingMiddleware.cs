namespace Biblioteca.Api
{
    public class RegraDeNegocioException : Exception
    {
        public RegraDeNegocioException(string m) : base(m) { }
    }

    public class NaoEncontradoException : Exception
    {
        public NaoEncontradoException(string m) : base(m) { }
    }

    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlingMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (NaoEncontradoException ex) { await Escrever(context, 404, ex.Message); }
            catch (RegraDeNegocioException ex) { await Escrever(context, 400, ex.Message); }
        }

        private static Task Escrever(HttpContext context, int status, string mensagem)
        {
            context.Response.StatusCode = status;
            return context.Response.WriteAsJsonAsync(new { erro = mensagem });
        }
    }
}
