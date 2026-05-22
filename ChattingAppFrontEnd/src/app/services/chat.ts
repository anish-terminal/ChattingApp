import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { OnBoardRequest } from '../model/on-board-request';
import { authenticateUser } from '../model/authenticateUser';

@Injectable({
  providedIn: 'root',
})
export class Chat {

   private baseURL = 'http://localhost:5181/api';

  constructor(private http : HttpClient) {
    
  }

  login(data: OnBoardRequest)
  {
    debugger;
    return this.http.post(`${this.baseURL}/user/login`,data);
  }

  authenticate(data: authenticateUser)
  {
    return this.http.post(`${this.baseURL}/user/authenticate`,data);
  }

  getChatList()
  {
    return this.http.get(`${this.baseURL}/chat/chatlist`);
  }
}
