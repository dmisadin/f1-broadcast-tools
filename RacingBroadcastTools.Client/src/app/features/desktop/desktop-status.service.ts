import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';

export type TelemetryState = 'Stopped' | 'Listening' | 'Receiving' | 'PortInUse' | 'Failed';

export interface TelemetryStatus {
    state: TelemetryState;
    game: string | null;
    port: number;
    error: string | null;
}

interface TelemetryRetryResult {
    retried: boolean;
    status: TelemetryStatus;
}

interface DemoDataSettings {
    isEnabled: boolean;
}

@Injectable({ providedIn: 'root' })
export class DesktopStatusService {
    private readonly http = inject(HttpClient);

    getTelemetryStatus(): Promise<TelemetryStatus> {
        return firstValueFrom(this.http.get<TelemetryStatus>(`${environment.apiUrl}/telemetry/status`));
    }

    retryTelemetry(): Promise<TelemetryRetryResult> {
        return firstValueFrom(this.http.post<TelemetryRetryResult>(`${environment.apiUrl}/telemetry/retry`, null));
    }

    async isDemoDataEnabled(): Promise<boolean> {
        const settings = await firstValueFrom(this.http.get<DemoDataSettings>(`${environment.apiUrl}/demo-data`));
        return settings.isEnabled;
    }

    async setDemoDataEnabled(isEnabled: boolean): Promise<void> {
        await firstValueFrom(this.http.put<void>(`${environment.apiUrl}/demo-data`, { isEnabled }));
    }
}
