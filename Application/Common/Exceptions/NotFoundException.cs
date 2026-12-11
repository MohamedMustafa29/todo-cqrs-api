namespace Application.Common.Exceptions;

public class NotFoundException(string entity ,Guid id ):Exception($"The {entity} with {id} Not Found");
