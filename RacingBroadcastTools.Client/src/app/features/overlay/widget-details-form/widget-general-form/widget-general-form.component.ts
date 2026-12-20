import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { FormField, FormRoot } from '@angular/forms/signals';
import { SharedFormService } from '../../../../shared/services/shared-form.service';

@Component({
    selector: 'widget-general-form',
    imports: [FormField, FormRoot],
    templateUrl: './widget-general-form.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    styleUrl: './widget-general-form.component.css'
})
export class WidgetGeneralFormComponent {
    readonly form = inject(SharedFormService).form;
}
