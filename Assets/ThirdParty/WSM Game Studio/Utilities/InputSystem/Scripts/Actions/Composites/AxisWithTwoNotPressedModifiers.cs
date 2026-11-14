using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.InputSystem.Processors;
using System.ComponentModel;

namespace WSMGameStudio.Utilities.InputSystem
{
#if UNITY_EDITOR
    [InitializeOnLoad]
#endif
    [DisplayStringFormat("!{notPressed1} + !{notPressed2} + ({negative}/{positive})")]
    [DisplayName("Positive/Negative With Two Not Pressed Modifiers")]
    public class AxisWithTwoNotPressedModifiers : InputBindingComposite<float>
    {
        [InputControl(layout = "Button")] public int notPressed1;
        [InputControl(layout = "Button")] public int notPressed2;
        [InputControl(layout = "Button")] public int negative = 0;
        [InputControl(layout = "Button")] public int positive = 0;

        [Tooltip("Value to return when the negative side is fully actuated")]
        public float minValue = -1;
        [Tooltip("Value to return when the positive side is fully actuated")]
        public float maxValue = 1;
        [Tooltip("If both the positive and negative side are actuated, decides what value to return")]
        public WhichSideWins whichSideWins = WhichSideWins.Neither;

        public float midPoint => (maxValue + minValue) / 2;

        public override float ReadValue(ref InputBindingCompositeContext context)
        {
            if (!context.ReadValueAsButton(notPressed1) && !context.ReadValueAsButton(notPressed2))
            {
                var negativeValue = context.ReadValue<float>(negative);
                var positiveValue = context.ReadValue<float>(positive);

                var negativeIsPressed = negativeValue > 0;
                var positiveIsPressed = positiveValue > 0;

                if (negativeIsPressed == positiveIsPressed)
                {
                    switch (whichSideWins)
                    {
                        case WhichSideWins.Negative:
                            return -negativeValue;

                        case WhichSideWins.Positive:
                            return positiveValue;

                        case WhichSideWins.Neither:
                            return midPoint;
                    }
                }

                if (negativeIsPressed)
                    return -negativeValue;

                return positiveValue;
            }

            return default;
        }

        public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
        {
            var value = ReadValue(ref context);
            if (value < midPoint)
            {
                value = Mathf.Abs(value - midPoint);
                return NormalizeProcessor.Normalize(value, 0, Mathf.Abs(minValue), 0);
            }

            value = Mathf.Abs(value - midPoint);
            return NormalizeProcessor.Normalize(value, 0, Mathf.Abs(maxValue), 0);
        }

        static AxisWithTwoNotPressedModifiers()
        {
            UnityEngine.InputSystem.InputSystem.RegisterBindingComposite<AxisWithTwoNotPressedModifiers>();
        }

        [RuntimeInitializeOnLoadMethod]
        static void Init() { }
    }
}