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
    [DisplayStringFormat("{pressed} + !{notPressed} + {button}")]
    [DisplayName("Binding With Pressed And Not Pressed Modifiers")]
    public class BindingWithPressedAndNotPressed : InputBindingComposite<float>
    {
        [InputControl(layout = "Button")] public int pressed;
        [InputControl(layout = "Button")] public int notPressed;
        [InputControl(layout = "Button")] public int button;

        public override float ReadValue(ref InputBindingCompositeContext context)
        {
            if (context.ReadValueAsButton(pressed) && !context.ReadValueAsButton(notPressed))
                return context.ReadValue<float>(button);

            return default;
        }

        public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
        {
            return ReadValue(ref context);
        }

        static BindingWithPressedAndNotPressed()
        {
            UnityEngine.InputSystem.InputSystem.RegisterBindingComposite<BindingWithPressedAndNotPressed>();
        }

        [RuntimeInitializeOnLoadMethod]
        static void Init() { }
    }
}