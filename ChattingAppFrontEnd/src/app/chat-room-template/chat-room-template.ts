import { Component } from '@angular/core';
import { ChatMessageTemplate } from "../chat-message-template/chat-message-template";
import { HttpClient } from '@angular/common/http';
import { Chat } from '../services/chat';

@Component({
  selector: 'app-chat-room-template',
  imports: [ChatMessageTemplate],
  templateUrl: './chat-room-template.html',
  styleUrl: './chat-room-template.css',
})
export class ChatRoomTemplate {

  chatList : any[] = [];

  constructor(private service : Chat) {
  }

  getChatList()
  {
    this.service.getChatList().subscribe({
      next : (res : any) => {
        this.chatList = res || [];
      },
      error: (err) => {
        console.log(err);
        this.chatList = [];
      }
    }) 
  }
}
