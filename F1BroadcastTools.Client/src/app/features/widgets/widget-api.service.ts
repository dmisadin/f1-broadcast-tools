import { inject, Injectable } from '@angular/core';
import { RestService } from '../../core/services/rest.service';

@Injectable({
    providedIn: 'root'
})
export class WidgetApiService {
    private restService = inject(RestService);

    getData<T>(widgetKey: string) {
        return this.restService.get<T>(`/widgets/${widgetKey}`);
    }

    getSettings<T>(widgetKey: string) {
        return this.restService.get<T>(`/widgets/${widgetKey}/settings`);
    }

    updateSettings<T>(widgetKey: string, settings: T) {
        return this.restService.post(`/widgets/${widgetKey}/settings`, settings);
    }

    getSocketUrl(widgetKey: string) {
        return `ws://localhost:5000/ws/${widgetKey}`;
    }
}
