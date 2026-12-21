import { Routes } from '@angular/router';
import { MainLayout } from './layouts/main-layout/main-layout';
import { authenticatedMatchGuard, authGuard } from '@core/auth/auth-guard';
import { Home } from '@features/home/home';
import { AuthLayout } from './layouts/auth-layout/auth-layout';
import { guestGuard } from '@core/auth/guest-guard';
import { Login } from '@features/auth/login/login';
import { Register } from '@features/auth/register/register';
import { Landing } from '@features/landing/landing';
import { Backlog } from '@features/backlog/backlog';
import { Reviews } from '@features/reviews/reviews';
import { Profile } from '@features/profile/profile';

export const routes: Routes = [
    // Authenticated routes
    {
        path: '',
        component: MainLayout,
        canMatch: [authenticatedMatchGuard],
        canActivate: [authGuard],
        children: [
            {
                path: '',
                component: Home,
                pathMatch: 'full'
            },
            {
                path: 'backlog',
                component: Backlog
            },
            {
                path: 'reviews',
                component: Reviews
            },
            {
                path: 'profile',
                component: Profile
            }
        ]
    },

    // Public landing page
    {
        path: '',
        component: Landing,
        pathMatch: 'full',
        canActivate: [guestGuard]
    },

    // Authentication pages
    {
        path: '',
        component: AuthLayout,
        canActivate: [guestGuard],
        children: [
            {
                path: 'login',
                component: Login
            },
            {
                path: 'register',
                component: Register
            }
        ]
    },

    // Unknown routes
    {
        path: '**',
        redirectTo: ''
    }
];
