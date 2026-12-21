namespace InternetCafe.Api.Exceptions;

// Service katmanı HTTP bilmez; yalnızca bu hataları fırlatır.
// HTTP durum koduna çevirme işini ExceptionHandlingMiddleware yapar.

/// <summary>İstenen kayıt yok.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>Gönderilen veri geçersiz.</summary>
public class InvalidInputException : Exception
{
    public InvalidInputException(string message) : base(message) { }
}

/// <summary>İşlem bir iş kuralıyla veya başka bir kayıtla çakışıyor.</summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
