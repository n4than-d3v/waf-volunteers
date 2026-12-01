import { Routes } from '@angular/router';
import { ReceptionDashboardComponent } from './reception/dashboard/component';
import { ReceptionAdmissionComponent } from './reception/admission/component';
import { ReceptionPaymentComponent } from './reception/payment/component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  { path: 'dashboard', component: ReceptionDashboardComponent },
  { path: 'admission', component: ReceptionAdmissionComponent },
  { path: 'payment', component: ReceptionPaymentComponent },
];
