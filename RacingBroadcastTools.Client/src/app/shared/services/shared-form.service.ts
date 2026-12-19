import { Injectable, signal } from '@angular/core';
import { form, required } from '@angular/forms/signals';

export interface WidgetPosition {
    positionX: number | null;
    positionY: number | null;
}

@Injectable()
export class SharedFormService {
    readonly model = signal<WidgetPosition>({ positionX: 0, positionY: 0 });
    readonly form = form(this.model, s => {
        required(s.positionX);
        required(s.positionY);
    });
}
