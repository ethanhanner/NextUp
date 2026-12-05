import { Injectable, signal } from '@angular/core';
import { Toast, ToastType } from './toast-models';

@Injectable({
    providedIn: 'root'
})
export class ToastService {
    private readonly _toasts = signal<Toast[]>([]);
    readonly toasts = this._toasts.asReadonly();

    success(message: string, duration = 6000): void {
        this.show(message, 'success', duration);
    }

    error(message: string, duration = 6000): void {
        this.show(message, 'error', duration);
    }

    warning(message: string, duration = 6000): void {
        this.show(message, 'warning', duration);
    }

    info(message: string, duration = 6000): void {
        this.show(message, 'info', duration);
    }

    remove(id: string): void {
        this._toasts.update(toasts =>
            toasts.filter(t => t.id !== id)
        );
    }

    clear(): void {
        this._toasts.set([]);
    }

    private show(message: string, type: ToastType, duration: number): void {
        const toast: Toast = {
            id: crypto.randomUUID(),
            message,
            type,
            duration
        };

        this._toasts.update(toasts => [...toasts, toast]);

        setTimeout(() => {
            this.remove(toast.id);
        }, duration);
    }
}
