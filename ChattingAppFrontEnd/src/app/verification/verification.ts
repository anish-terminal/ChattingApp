import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Chat } from '../services/chat';
import { OnBoardRequest } from '../model/on-board-request';
import { authenticateUser } from '../model/authenticateUser';
import { Router } from '@angular/router';

@Component({
  selector: 'app-verification',
  imports: [FormsModule, ReactiveFormsModule],
  templateUrl: './verification.html',
  styleUrl: './verification.css',
  standalone: true,
})
export class Verification {

  formgroup : FormGroup;
  otpmodel : OnBoardRequest = {
    Email : '',
    FullName : ''
  };

  loginmodel : authenticateUser = {
    Email : this.otpmodel.Email,
    OTP : ''
  };

 isOtpSent : Boolean = false;

  constructor(private service : Chat, private router: Router, private form : FormBuilder) {  
    this.formgroup =  form.group({
      Email : ['',[Validators.required, Validators.email]],
      FullName : ['', [Validators.required]]
    })
  }

  isValidEmail(email: string): boolean {
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return regex.test(email);
}

isFormValid(): boolean {
  debugger;
  return this.isValidEmail(this.otpmodel.Email) && this.otpmodel.FullName.trim() !== '';
}

  GetOtp(){
    debugger;
    this.service.login(this.otpmodel).subscribe({
      next: (res) => {
        this.isOtpSent = true;
        console.log('success',res);
      },
      error: (err) => {
        console.log('Error', err);
      },
    })
  }

   login(){
    this.service.authenticate(this.loginmodel).subscribe({
      next: (res) => {
        this.router.navigate(['/chat']);
        console.log('success',res);
      },
      error: (err) => {
        console.log('Error', err);
      },
    })
  }
}
