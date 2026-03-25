namespace LearningPlatformApp.Interfaces;

public interface IQueryAttributablePage<T>
{
    void ApplyParameter(T parameter);
}
