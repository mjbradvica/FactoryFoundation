// <copyright file="WidgetFactory.cs" company="Simplex Software LLC">
// Copyright (c) Simplex Software LLC. All rights reserved.
// </copyright>

namespace FactoryFoundation.Samples.Widgets
{
    /// <summary>
    /// Defines a factory for <see cref="Widget"/> objects.
    /// </summary>
    public class WidgetFactory :
        ICanTranslate<Widget, WidgetResponse>,
        ICanTranslate<Widget, CompactWidget>,
        ICanTranslate<CreateWidgetRequest, Widget>
    {
        /// <inheritdoc/>
        public Widget TranslateTo(CreateWidgetRequest first)
        {
            var envelope = FactoryHelpers.TryCreateValidate(() => new Widget
            {
                Name = first.Name,
                Cost = first.Cost,
            });

            return envelope.IsInvalid ? Widget.Empty() : envelope.Entity;
        }

        /// <inheritdoc/>
        WidgetResponse ICanTranslate<Widget, WidgetResponse>.TranslateTo(Widget first)
        {
            return new WidgetResponse
            {
                Id = first.Id,
                Name = first.Name,
                Cost = first.Cost,
            };
        }

        /// <inheritdoc/>
        CompactWidget ICanTranslate<Widget, CompactWidget>.TranslateTo(Widget first)
        {
            return new CompactWidget
            {
                Summary = $"Widget is: {first.Id} - {first.Name} and costs: {first.Cost}.",
            };
        }
    }
}
