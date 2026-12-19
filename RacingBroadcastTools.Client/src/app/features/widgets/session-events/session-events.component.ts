import { Component, OnDestroy, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { WidgetBaseComponent } from '../widget-base.component';
import { WidgetApiService } from '../widget-api.service';
import { SessionEvent, SessionEventsKey } from './session-events.model';
import { WebSocketService } from '../../../core/services/websocket.service';

@Component({
	selector: 'session-events',
	imports: [],
	templateUrl: './session-events.component.html',
	styleUrl: './session-events.component.css',
	changeDetection: ChangeDetectionStrategy.OnPush,
	providers: [WebSocketService]
})
export class SessionEventsComponent extends WidgetBaseComponent<SessionEvent> implements OnInit, OnDestroy {
	events = signal<SessionEvent[]>([]);

	constructor(private webSocketService: WebSocketService<SessionEvent>,
		private widgetApi: WidgetApiService) {
		super();
	}

	ngOnInit(): void {
		this.webSocketService.connect(this.widgetApi.getSocketUrl(SessionEventsKey));

		this.webSocketService.onMessage().subscribe((data: SessionEvent) => {
			this.setState(data);
		});
	}

    ngOnDestroy(): void {
        this.webSocketService.disconnect();
    }

	protected override setState(event: SessionEvent): void {
		this.events.update(current => [...current, event]);

		setTimeout(() => this.removeEvent(event.id), 8000);
	}

	private removeEvent(id: number): void {
		this.events.update(current => current.filter(e => e.id !== id));
	}
}
