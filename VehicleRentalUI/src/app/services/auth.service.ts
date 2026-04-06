import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  
  // REPLACE 7123 WITH YOUR ACTUAL .NET PORT
  private apiUrl = 'https://localhost:7038/api/Auth'; 

  // BehaviorSubject holds the current user state so other components can react to it
  currentUser = new BehaviorSubject<any>(null);

  constructor() {
    // Check if user is already logged in on page refresh
    const storedUser = localStorage.getItem('user');
    if (storedUser) {
      this.currentUser.next(JSON.parse(storedUser));
    }
  }

  register(data: any) {
    return this.http.post(`${this.apiUrl}/register`, data);
  }

  login(data: any) {
    return this.http.post(`${this.apiUrl}/login`, data).pipe(
      tap((response: any) => {
        // Save user details to local storage
        localStorage.setItem('user', JSON.stringify(response));
        this.currentUser.next(response);
      })
    );
  }

  logout() {
    localStorage.removeItem('user');
    this.currentUser.next(null);
    this.router.navigate(['/login']);
  }
}