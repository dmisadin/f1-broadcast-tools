import { HttpClient } from '@angular/common/http';
import { inject, Injectable, OnDestroy, signal } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { WebSocketService } from '../../core/services/websocket.service';
import { environment } from '../../../environments/environment';
import { OverlayLayout } from './overlay-layout.model';

@Injectable({ providedIn: 'root' })
export class OverlayLayoutService implements OnDestroy {
    private readonly http = inject(HttpClient);
    private readonly socket = new WebSocketService<OverlayLayout>();
    private readonly state = signal<OverlayLayout | null>(null);

    readonly layout = this.state.asReadonly();

    constructor() {
        this.socket.onMessage().subscribe(layout => this.state.set(layout));
        this.socket.connect(`${environment.socketUrl}/overlay-layout`);
    }

    ngOnDestroy(): void {
        this.socket.disconnect();
    }

    setEditing(isEditing: boolean): Promise<void> {
        return this.put('/overlay-layout/editing', { isEditing });
    }

    setVisible(key: string, isVisible: boolean): Promise<void> {
        return this.put(`/overlay-layout/widgets/${key}/visibility`, { isVisible });
    }

    moveTo(key: string, x: number, y: number): Promise<void> {
        return this.put(`/overlay-layout/widgets/${key}/position`, { x, y });
    }

    setScale(key: string, scale: number): Promise<void> {
        return this.put(`/overlay-layout/widgets/${key}/scale`, { scale });
    }

    reset(key: string): Promise<void> {
        return this.send(this.http.post<void>(`${environment.apiUrl}/overlay-layout/widgets/${key}/reset`, null));
    }

    private put(path: string, body: unknown): Promise<void> {
        return this.send(this.http.put<void>(`${environment.apiUrl}${path}`, body));
    }

    private async send(request: Observable<unknown>): Promise<void> {
        try {
            await firstValueFrom(request);
        } catch (error) {
            console.error('Overlay layout request failed', error);
        }
    }
}
