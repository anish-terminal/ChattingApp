import { Routes } from '@angular/router';
import { Verification } from './verification/verification';
import { ChatRoomTemplate } from './chat-room-template/chat-room-template';
import { Login } from './login/login';
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [
    {path: '', component: Login},
    {path: '/login', component: Login},
    {path: 'verification', component: Verification},
    {path: 'chat' , component: ChatRoomTemplate, canActivate: [authGuard]}
];
