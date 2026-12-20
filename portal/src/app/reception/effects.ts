import { inject, Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { HttpClient } from '@angular/common/http';
import { map, switchMap, catchError } from 'rxjs/operators';
import { of } from 'rxjs';
import {
  getFirstTimePatientAdmissions,
  getFirstTimePatientAdmissionsFailure,
  getFirstTimePatientAdmissionsSuccess,
  getReceptionDashboard,
  getReceptionDashboardFailure,
  getReceptionDashboardSuccess,
  searchPeople,
  searchPeopleFailure,
  searchPeopleSuccess,
  admitPatient,
  admitPatientFailure,
  admitPatientSuccess,
  getMostRecentPeople,
  getMostRecentPeopleSuccess,
  getMostRecentPeopleFailure,
  getMerchandise,
  getMerchandiseSuccess,
  getMerchandiseFailure,
  takePayment,
  takePaymentSuccess,
  takePaymentFailure,
  getFirstTimeReceptionPayments,
  getFirstTimeReceptionPaymentsSuccess,
  getFirstTimeReceptionPaymentsFailure,
} from './actions';
import {
  FirstTimePatientAdmissions,
  FirstTimeReceptionPayments,
  MerchandiseCategory,
  RecentPeopleResults,
  ReceptionDashboard,
  SearchPeopleResults,
} from './state';
import { Router } from '@angular/router';
// import {} from './actions';
// import {} from './state';

@Injectable()
export class ReceptionEffects {
  actions$ = inject(Actions);
  http = inject(HttpClient);
  router = inject(Router);

  getReceptionDashboard$ = createEffect(() =>
    this.actions$.pipe(
      ofType(getReceptionDashboard),
      switchMap((action) =>
        this.http.get<ReceptionDashboard>('reception/dashboard').pipe(
          map((dashboard) => getReceptionDashboardSuccess({ dashboard })),
          catchError((_) => of(getReceptionDashboardFailure())),
        ),
      ),
    ),
  );

  getMerchandise$ = createEffect(() =>
    this.actions$.pipe(
      ofType(getMerchandise),
      switchMap((action) =>
        this.http.get<MerchandiseCategory[]>('reception/merchandise').pipe(
          map((merchandise) => getMerchandiseSuccess({ merchandise })),
          catchError((_) => of(getMerchandiseFailure())),
        ),
      ),
    ),
  );

  searchPeople$ = createEffect(() =>
    this.actions$.pipe(
      ofType(searchPeople),
      switchMap((action) =>
        this.http
          .get<SearchPeopleResults>('reception/people?text=' + action.text)
          .pipe(
            map((results) => searchPeopleSuccess({ results })),
            catchError((_) => of(searchPeopleFailure())),
          ),
      ),
    ),
  );

  getMostRecentPeople$ = createEffect(() =>
    this.actions$.pipe(
      ofType(getMostRecentPeople),
      switchMap((action) =>
        this.http.get<RecentPeopleResults>('reception/recent-people').pipe(
          map((results) => getMostRecentPeopleSuccess({ results })),
          catchError((_) => of(getMostRecentPeopleFailure())),
        ),
      ),
    ),
  );

  getFirstTimePatientAdmissions$ = createEffect(() =>
    this.actions$.pipe(
      ofType(getFirstTimePatientAdmissions),
      switchMap((action) =>
        this.http
          .get<FirstTimePatientAdmissions>('reception/first-time-admissions')
          .pipe(
            map((admissions) =>
              getFirstTimePatientAdmissionsSuccess({ admissions }),
            ),
            catchError((_) => of(getFirstTimePatientAdmissionsFailure())),
          ),
      ),
    ),
  );

  getFirstTimeReceptionPayments$ = createEffect(() =>
    this.actions$.pipe(
      ofType(getFirstTimeReceptionPayments),
      switchMap((action) =>
        this.http
          .get<FirstTimeReceptionPayments>('reception/first-time-payments')
          .pipe(
            map((payments) =>
              getFirstTimeReceptionPaymentsSuccess({ payments }),
            ),
            catchError((_) => of(getFirstTimeReceptionPaymentsFailure())),
          ),
      ),
    ),
  );

  admitPatient$ = createEffect(() =>
    this.actions$.pipe(
      ofType(admitPatient),
      switchMap((action) =>
        this.http.post(`reception/admit-patient`, action.admission).pipe(
          map(() => admitPatientSuccess()),
          catchError(() => of(admitPatientFailure())),
        ),
      ),
    ),
  );

  admitPatientSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(admitPatientSuccess),
      switchMap((_) => {
        this.router.navigateByUrl('/reception');
        return of(getReceptionDashboard());
      }),
    ),
  );

  takePayment$ = createEffect(() =>
    this.actions$.pipe(
      ofType(takePayment),
      switchMap((action) =>
        this.http.post(`reception/take-payment`, action.payment).pipe(
          map(() => takePaymentSuccess()),
          catchError(() => of(takePaymentFailure())),
        ),
      ),
    ),
  );

  takePaymentSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(takePaymentSuccess),
      switchMap((_) => {
        this.router.navigateByUrl('/reception');
        return of(getReceptionDashboard());
      }),
    ),
  );
}
