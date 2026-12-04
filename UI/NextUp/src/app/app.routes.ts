import { Routes } from '@angular/router';
import { Home } from '../features/home/home';
import { Register } from '../features/account/register/register';
import { Login } from '../features/account/login/login';

export const routes: Routes = [
    { path: '', component: Home },
    { path: 'register', component: Register},
    { path: 'login', component: Login },
    { path: '**', component: Home }
];
