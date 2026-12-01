import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SpinnerComponent } from '../../shared/spinner/component';
import { AsyncPipe, CurrencyPipe, DatePipe } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { ReceptionDashboard, Wrapper } from '../state';
import { selectReceptionDashboard } from '../selectors';
import { getReceptionDashboard } from '../actions';

@Component({
  selector: 'reception-dashboard',
  standalone: true,
  templateUrl: './component.html',
  styleUrls: ['./component.scss'],
  imports: [AsyncPipe, CurrencyPipe, RouterLink, SpinnerComponent],
})
export class ReceptionDashboardComponent implements OnInit {
  dashboard$: Observable<Wrapper<ReceptionDashboard>>;

  constructor(private store: Store) {
    this.dashboard$ = store.select(selectReceptionDashboard);
  }

  ngOnInit() {
    this.store.dispatch(getReceptionDashboard());
  }
}
