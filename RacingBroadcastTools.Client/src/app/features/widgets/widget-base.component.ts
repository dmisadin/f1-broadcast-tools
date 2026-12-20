import { ChangeDetectionStrategy, Component, input } from "@angular/core";

@Component({
    template: '',
})
export abstract class WidgetBaseComponent<TViewModel> {
    placeholderData = input<TViewModel>();

    protected abstract setState(data: TViewModel): void;
}