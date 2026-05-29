namespace ContactManager.Core.Common.Exceptions;

public class EntityNotFoundException : Exception
{
	public EntityNotFoundException(string name, object key)
		: base ($"Сущность \"{name}\" с идентификатором ({key}) не найдена")
	{

	}
}
