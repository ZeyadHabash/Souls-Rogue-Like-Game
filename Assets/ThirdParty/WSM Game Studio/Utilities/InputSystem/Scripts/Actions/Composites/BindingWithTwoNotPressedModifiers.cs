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
    [DisplayStringFormat("!{notPressed1} + !{notPressed2} + {button}")]
    [DisplayName("Binding With Two Not Pressed Modifiers")]
    public class BindingWithTwoNotPressedModifiers : InputBindingComposite<float>
    {
        [InputControl(layout = "Button")] public int notPressed1;
        [InputControl(layout = "Button")] public int notPressed2;
        [InputControl(layout = "Button")] public int button;

        public override float ReadValue(ref InputBindingCompositeContext context)
        {
            if (!context.ReadValueAsButton(notPressed1) && !context.ReadValueAsButton(notPressed2))
                return context.ReadValue<float>(button);

            return default;
        }

        public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
        {
            return ReadValue(ref context);
        }

        static BindingWithTwoNotPressedModifiers()
        {
            UnityEngine.InputSystem.InputSystem.RegisterBindingComposite<BindingWithTwoNotPressedModifiers>();
        }

        [RuntimeInitializeOnLoadMethod]
        static void Init() { }
    }
}