import { Component, ChangeDetectionStrategy, signal } from '@angular/core';
import { form, FormField, FormRoot, required } from '@angular/forms/signals';
import { ModalDialogComponent } from "../../../shared/components/modal-dialog/modal-dialog.component";
import { BaseFormComponent } from '../../../shared/components/forms/base-form.component';
import { NavigationService } from '../../../core/services/navigation.service';
import { OverlayEndpoints } from '../../../shared/constants/apiUrls';

@Component({
    selector: 'overlay-form',
    imports: [ModalDialogComponent, FormField, FormRoot],
    templateUrl: './overlay-form.component.html',
    styleUrl: './overlay-form.component.css',
    changeDetection: ChangeDetectionStrategy.OnPush,
    providers: [NavigationService]
})
export class OverlayFormComponent extends BaseFormComponent {
    readonly overlayForm = form(signal({ title: '' }), s => {
        required(s.title);
    });

    onFormSubmit() {
        if (this.overlayForm().invalid())
            return;

        this.isLoading.set(true);
        this.restService.save(OverlayEndpoints.add, this.overlayForm().value())
            .subscribe({
                next: newId => {this.isLoading.set(false); this.navigationService.navigateToRelative('../' + newId)},
                error: error => console.error(error),
                complete: () => console.info('complete')
            });
    }

    onFormDiscard() {
        this.navigationService.navigateToParent(!!this.entityId);
    }
}
