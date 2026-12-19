import { signal, inject, Component, ChangeDetectionStrategy } from "@angular/core";
import { NavigationService } from "../../../core/services/navigation.service";

@Component({
    template: '',
    changeDetection: ChangeDetectionStrategy.OnPush,
    providers: [NavigationService]
})
export abstract class BaseListComponent {
    isLoading = signal(false);

    protected abstract pageTitle: string;

    protected navigationService = inject(NavigationService);
}