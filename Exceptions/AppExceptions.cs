namespace BancoApi.Exceptions;

/// <summary>Regra de negocio violada (HTTP 400).</summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}

/// <summary>Recurso inexistente (HTTP 404).</summary>
public class NaoEncontradoException : Exception
{
    public NaoEncontradoException(string mensagem) : base(mensagem) { }
}

/// <summary>Usuario autenticado, mas sem permissao (HTTP 403).</summary>
public class AcessoNegadoException : Exception
{
    public AcessoNegadoException(string mensagem) : base(mensagem) { }
}

/// <summary>Dado ja existente (HTTP 409).</summary>
public class ConflitoException : Exception
{
    public ConflitoException(string mensagem) : base(mensagem) { }
}

/// <summary>Credenciais ou token invalidos (HTTP 401).</summary>
public class NaoAutenticadoException : Exception
{
    public NaoAutenticadoException(string mensagem) : base(mensagem) { }
}
