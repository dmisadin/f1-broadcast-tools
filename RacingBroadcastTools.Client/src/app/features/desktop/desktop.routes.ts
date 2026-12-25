import { Routes } from '@angular/router';

export const DESKTOP_ROUTES: Routes = [
    {
        path: '',
        loadComponent: () => import('./desktop-home/desktop-home.component').then(c => c.DesktopHomeComponent),
    },
    {
        path: 'overlay',
        loadComponent: () => import('./desktop-overlay/desktop-overlay.component').then(c => c.DesktopOverlayComponent),
    },
    {
        path: 'widgets/:key',
        loadComponent: () => import('./widget-source/widget-source.component').then(c => c.WidgetSourceComponent),
    },
];
