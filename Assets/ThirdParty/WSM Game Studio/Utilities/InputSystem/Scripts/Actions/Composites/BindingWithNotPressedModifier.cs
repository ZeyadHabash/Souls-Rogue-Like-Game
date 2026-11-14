using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;
using System.ComponentModel;

namespace WSMGameStudio.Utilities.InputSystem
{
#if UNITY_EDITOR
    [InitializeOnLoad]
#endif
    [DisplayStringFormat("!{notPressed} + {button}")]
    [DisplayName("Binding With Not Pressed Modifier")]
    public class BindingWithNotPressedModifier : InputBindingComposite<float>
    {
        [InputControl(layout = "Button")] public int notPressed;
        [InputControl(layout = "Button")] public int button;

        public override float ReadValue(ref InputBindingCompositeContext context)
        {
            if (!context.ReadValueAsButton(notPressed))
                return context.ReadValue<float>(button);

            return default;
        }

        public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
        {
            return ReadValue(ref context);
        }

        static BindingWithNotPressedModifier()
        {
            UnityEngine.InputSystem.InputSystem.RegisterBindingComposite<BindingWithNotPressedModifier>();
        }

        [RuntimeInitializeOnLoadMethod]
        static void Init() { }
    } 
}