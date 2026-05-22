import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Chat } from '../services/chat';
import { OnBoardRequest } from '../model/on-board-request';
import { authenticateUser } from '../model/authenticateUser';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [FormsModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
  standalone: true,
})
export class Login {

  formgroup : FormGroup;

  constructor(private service : Chat, private router: Router, private form : FormBuilder) {  
    this.formgroup =  form.group({
      Email : ['',[Validators.required, Validators.email]],
      FullName : ['', [Validators.required]],
      OTP : new FormControl({value: '', disabled: true}, Validators.required)
    })
  }

  ngOnInit(): void {
    const token = localStorage.getItem('token');

    if (token) {
      this.router.navigate(['/chat']);
    }
  }

  GetOtp(){
    debugger;
    let data : OnBoardRequest = this.formgroup.value
    this.service.login(data).subscribe({
      next: (res) => {
        this.formgroup.get("OTP")?.enable();
        console.log('success',res);
      },
      error: (err) => {
        console.log('Error', err);
      },
    })
  }

   login(){
    let data : authenticateUser = 
    {
      Email: this.formgroup.get("Email")?.value,
      OTP : this.formgroup.get("OTP")?.value
    }
    this.service.authenticate(data).subscribe({
      next: (res : any) => {
        localStorage.setItem('token', res)
        this.router.navigate(['/chat']);
        console.log('success',res);
      },
      error: (err) => {
        console.log('Error', err);
      },
    })
  }
}
