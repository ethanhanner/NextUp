import { Routes } from '@angular/router';
import { Home } from '../features/home/home';
import { Register } from '../features/account/register/register';
import { Login } from '../features/account/login/login';
import { authGuard } from '../core/auth/auth-guard';
import { adminGuard } from '../core/auth/admin-guard';
import { Backlog } from '../features/backlog/backlog';
import { Reviews } from '../features/reviews/reviews';
import { Admin } from '../features/admin/admin';

export const routes: Routes = [
    { path: '', component: Home },
    { path: 'register', component: Register},
    { path: 'login', component: Login },
    {
        path: '',
        runGuardsAndResolvers: 'always',
        canActivate: [authGuard],
        children: [
            { path: 'backlog', component: Backlog },
            { path: 'reviews', component: Reviews },
            { path: 'admin', component: Admin, canActivate: [adminGuard] }
        ]
    },
    { path: '**', component: Home }
];
