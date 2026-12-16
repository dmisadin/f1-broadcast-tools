import { signal, inject, Component, Injectable, input, ChangeDetectionStrategy } from "@angular/core";

@Component({ changeDetection: ChangeDetectionStrategy.Eager,
 template: '' })
export abstract class WidgetBaseComponent<TViewModel> {
    placeholderData = input<TViewModel>();

    protected abstract setState(data: TViewModel): void;
}