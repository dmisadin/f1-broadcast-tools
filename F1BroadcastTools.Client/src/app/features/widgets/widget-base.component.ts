import { ChangeDetectionStrategy, Component, input } from "@angular/core";

@Component({
    template: '',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export abstract class WidgetBaseComponent<TViewModel> {
    placeholderData = input<TViewModel>();

    protected abstract setState(data: TViewModel): void;
}