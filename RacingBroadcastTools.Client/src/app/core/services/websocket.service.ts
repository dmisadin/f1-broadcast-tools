import { Injectable } from '@angular/core';
import { Observable, Subject } from 'rxjs';

const initialReconnectDelay = 1000;
const maxReconnectDelay = 10000;

@Injectable()
export class WebSocketService<T> {
    private socket?: WebSocket;
    private messageSubject = new Subject<T>();
    private isConnected = false;
    private url?: string;
    private shouldReconnect = false;
    private reconnectDelay = initialReconnectDelay;
    private reconnectTimer?: ReturnType<typeof setTimeout>;

    connect(url: string): void {
        this.url = url;
        this.shouldReconnect = true;
        this.reconnectDelay = initialReconnectDelay;
        this.open();
    }

    private open(): void {
        if (!this.url) return;

        this.socket = new WebSocket(this.url);

        this.socket.onopen = () => {
            console.log('WebSocket connection established');
            this.isConnected = true;
            this.reconnectDelay = initialReconnectDelay;
        };

        this.socket.onmessage = (event: MessageEvent) => {
            const data: T = JSON.parse(event.data)
            this.messageSubject.next(data);
        };

        this.socket.onerror = (error) => {
            console.error('WebSocket error', error);
        };

        this.socket.onclose = () => {
            this.isConnected = false;
            console.log('WebSocket connection closed');
            this.scheduleReconnect();
        };
    }

    private scheduleReconnect(): void {
        if (!this.shouldReconnect) return;

        clearTimeout(this.reconnectTimer);
        this.reconnectTimer = setTimeout(() => this.open(), this.reconnectDelay);
        this.reconnectDelay = Math.min(this.reconnectDelay * 2, maxReconnectDelay);
    }
    /* DISABLED:
    sendMessage(message: string): void {
        if (this.isConnected && this.socket?.readyState === WebSocket.OPEN) {
            this.socket.send(message);
        } else {
            console.error('WebSocket is not open');
        }
    }
     */

    disconnect(): void{
        this.shouldReconnect = false;
        clearTimeout(this.reconnectTimer);
        this.socket?.close();
        console.log('WebSocket disconnected.');
    }

    onMessage(): Observable<T> {
        return this.messageSubject.asObservable();
    }
}
