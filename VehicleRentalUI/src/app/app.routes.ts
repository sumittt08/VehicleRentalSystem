import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { VehiclesComponent } from './components/vehicles/vehicles'; // ADD THIS
import { AdminDashboardComponent } from './components/admin-dashboard/admin-dashboard'; // ADD THIS

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'vehicles', component: VehiclesComponent }, // ADD THIS
  { path: 'admin-dashboard', component: AdminDashboardComponent }, // ADD THIS
  { path: '', redirectTo: '/login', pathMatch: 'full' }
];