namespace Conspectre.Abstractions;

using Components;

public interface IKeyBindable<T> where T : class
{
    KeyBindingCollection KeyBindings { get; }
    
    T WithKeyBindings(Action<KeyBindingBuilder<T>> configure);
    
    void SetupDefaultKeyBindings(KeyBindingBuilder<T> builder);
}