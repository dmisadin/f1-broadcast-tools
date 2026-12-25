import { Component, input } from "@angular/core";

@Component({
    template: '',
})
export abstract class WidgetBaseComponent<TViewModel> {
    placeholderData = input<TViewModel>();
    demo = input(false);

    protected abstract setState(data: TViewModel): void;
}