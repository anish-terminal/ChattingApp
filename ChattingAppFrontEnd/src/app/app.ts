import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ChatRoomTemplate } from './chat-room-template/chat-room-template';
import { Verification } from './verification/verification';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ChatRoomTemplate,Verification,FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('ChattingAppFrontEnd');
}
