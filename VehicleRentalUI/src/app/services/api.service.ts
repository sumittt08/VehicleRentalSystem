import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private http = inject(HttpClient);
  
  // MATCH YOUR BACKEND PORT HERE!
  private baseUrl = 'https://localhost:7038/api';

  // Vehicle Endpoints
  getAvailableVehicles() { return this.http.get(`${this.baseUrl}/Vehicles/available`); }
  addVehicle(data: any) { return this.http.post(`${this.baseUrl}/Vehicles`, data); }

  // Booking Endpoints
  createBooking(data: any) { return this.http.post(`${this.baseUrl}/Bookings`, data); }
  getAllBookings() { return this.http.get(`${this.baseUrl}/Bookings`); }
  getUserBookings(userId: number) { return this.http.get(`${this.baseUrl}/Bookings/user/${userId}`); }
  // Add this line
  cancelBooking(id: number) { return this.http.patch(`${this.baseUrl}/Bookings/${id}/cancel`, {}); }
}