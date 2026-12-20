import { ChangeDetectionStrategy, Component, input, model, output } from '@angular/core';
import { FormCheckboxControl } from '@angular/forms/signals';

@Component({
    selector: 'switch',
    styleUrl: './switch.component.css',
    templateUrl: './switch.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class SwitchComponent implements FormCheckboxControl {
    id = input.required<string>();
    checked = model(false);
    disabled = input(false);
    touch = output<void>();

    onInputChange(event: Event) {
        this.checked.set((event.target as HTMLInputElement).checked);
    }
}
