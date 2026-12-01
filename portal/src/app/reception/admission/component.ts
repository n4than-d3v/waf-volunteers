import {
  Component,
  OnDestroy,
  OnInit,
  Pipe,
  PipeTransform,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { SpinnerComponent } from '../../shared/spinner/component';
import { AsyncPipe } from '@angular/common';
import { Store } from '@ngrx/store';
import {
  debounceTime,
  distinctUntilChanged,
  Observable,
  Subscription,
  timer,
} from 'rxjs';
import {
  AdmitPatientCommand,
  FirstTimePatientAdmission,
  FirstTimePatientAdmissions,
  Person,
  SearchPeopleResults,
  SearchPeopleResultEntity,
  Wrapper,
  AdmitPatientFoundAt,
  isRescuer,
} from '../state';
import {
  selectReceptionAdmission,
  selectReceptionFirstTimeAdmissions,
  selectReceptionSearchPeopleResults,
} from '../selectors';
import {
  admitPatient,
  getFirstTimePatientAdmissions,
  searchPeople,
} from '../actions';
import {
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
} from '@angular/forms';
import {
  HighlightPipe,
  PersonAddressPipe,
  PersonEmailPipe,
  PersonNumberPipe,
  PeopleSearchComponent,
} from '../shared/people-search/component';

type SectionType =
  | 'person'
  | 'patient'
  | 'reasons'
  | 'foundAtRegular'
  | 'foundAtRescue'
  | 'initialLocation'
  | 'nest';

@Component({
  selector: 'reception-admission',
  standalone: true,
  templateUrl: './component.html',
  styleUrls: ['./component.scss'],
  imports: [
    AsyncPipe,
    FormsModule,
    ReactiveFormsModule,
    PersonAddressPipe,
    PersonNumberPipe,
    PersonEmailPipe,
    HighlightPipe,
    SpinnerComponent,
    PeopleSearchComponent,
  ],
})
export class ReceptionAdmissionComponent implements OnInit, OnDestroy {
  admission$: Observable<Wrapper<AdmitPatientCommand>>;
  firstTimeAdmissions$: Observable<Wrapper<FirstTimePatientAdmissions>>;

  isRescue: boolean = false;
  searchResultTerm = '';
  selectedPerson: SearchPeopleResultEntity | null = null;

  firstTimeSubscription: Subscription | null = null;
  formSubscription: Subscription | null = null;

  sections: { current: SectionType; allowNext: boolean; allowBack: boolean } = {
    current: 'person',
    allowNext: false,
    allowBack: false,
  };

  initialLocations = [
    { value: 'HC', name: 'Holding Cages', list: new Array(4) },
    { value: 'Pod', name: 'Pods', list: new Array(13) },
    { value: 'Tank', name: 'Tanks', list: new Array(7) },
  ];

  admissionReasons = [
    { image: '01_cat_attack', name: 'Cat attack' },
    { image: '02_predator_attack', name: 'Predator attack' },
    { image: '03_injured', name: 'Injured' },
    { image: '04_abandoned_orphaned', name: 'Abandoned/orphaned' },
    { image: '05_collapsed', name: 'Collapsed' },
    { image: '06_fallen_from_nest', name: 'Fallen from nest' },
    { image: '07_nest_disturbed', name: 'Nest disturbed' },
    { image: '08_rta', name: 'RTA' },
    { image: '09_behavioural', name: 'Behavioural' },
    { image: '10_illness_disease', name: 'Illness/disease' },
    { image: '11_mange', name: 'Mange' },
    { image: '12_grounded', name: 'Grounded' },
    { image: '13_out_in_daytime', name: 'Out in daytime' },
    { image: '14_doa', name: 'DOA' },
    { image: '15_domestic_racing_pigeon', name: 'Domestic/racing pigeon' },
    { image: '16_window_strike', name: 'Window strike' },
    { image: '17_trapped_entangled', name: 'Trapped/entangled' },
    { image: '18_transfer', name: 'Transfer' },
    { image: '19_other', name: 'Other' },
  ];

  speciesList = [
    {
      group: 'Land birds',
      list: [
        { image: 'pigeon', name: 'Pigeon/Dove' },
        { image: 'garden-bird', name: 'Garden bird' },
        { image: 'raptor', name: 'Raptor' },
        { image: 'corvid', name: 'Corvid' },
        { image: 'game-bird', name: 'Game bird' },
        {
          image: 'swallow',
          name: 'Housemartin/Swift/Swallow',
          display: 'Martin/Swift/Swallow',
        },
      ],
    },
    {
      group: 'Mammals',
      list: [
        { image: 'hedgehog', name: 'Hedgehog' },
        { image: 'fox', name: 'Fox' },
        { image: 'badger', name: 'Badger' },
        { image: 'bat', name: 'Bat' },
        { image: 'deer', name: 'Deer' },
        { image: 'rabbit', name: 'Rabbit' },
        { image: 'rodent', name: 'Rodent' },
        { image: 'squirrel', name: 'Squirrel' },
      ],
    },
    {
      group: 'Water birds',
      list: [
        { image: 'duck', name: 'Duck' },
        { image: 'goose', name: 'Goose' },
        { image: 'gull', name: 'Gull' },
        { image: 'swan', name: 'Swan' },
        { image: 'water-bird', name: 'Waterbird' },
      ],
    },
    {
      group: 'Other',
      list: [
        { image: 'frog', name: 'Amphibian' },
        { image: 'lizard', name: 'Reptile' },
        { image: 'other', name: 'Other' },
      ],
    },
  ];

  form = new FormGroup({
    hasVisitedBefore: new FormControl<'Y' | 'N' | null>(null),
    firstTimeAdmission: new FormControl<number | null>(null),
    person: new FormControl<number | null>(null),
    species: new FormControl<string | null>(null),
    reasons: new FormControl<string | null>(''),
    foundAt: new FormControl<'Home' | 'Elsewhere' | null>(null),
    foundElsewhere: new FormControl<string | null>(null),

    isRescue: new FormControl<boolean>(false),
    rescueName: new FormControl<string | null>(''),
    rescueNumber: new FormControl<string | null>(''),
    rescueLocation: new FormControl<string | null>(''),

    initialLocation: new FormControl<string | null>(''),

    isNest: new FormControl<'Y' | 'N' | null>('N'),
    count: new FormControl<number>(1),
  });

  constructor(private store: Store) {
    this.admission$ = store.select(selectReceptionAdmission);
    this.firstTimeAdmissions$ = store.select(
      selectReceptionFirstTimeAdmissions,
    );
  }

  selectFirstTimeAdmission(admission: FirstTimePatientAdmission) {
    this.selectedPerson = admission.references[0].entity;
    this.form.controls.person.setValue(this.selectedPerson.id);
    this.form.controls.firstTimeAdmission.setValue(admission.entity.id);
  }

  selectPerson(person: Person) {
    this.selectedPerson = person;
    this.isRescue = this.isRescuer(person);
    this.form.controls.person.setValue(this.selectedPerson.id);
    this.form.controls.isRescue.setValue(this.isRescue);
    this.form.controls.firstTimeAdmission.setValue(null);
  }

  selectSpecies(species: string) {
    this.form.controls.species.setValue(species);
  }

  toggleReason(reason: string) {
    let reasons = (this.form.value.reasons || '')
      .split(',')
      .filter((r) => r !== '');

    const index = reasons.indexOf(reason);

    if (index !== -1) {
      reasons.splice(index, 1);
    } else {
      reasons.push(reason);
    }

    this.form.controls.reasons.setValue(reasons.join(','));
  }

  isReasonSelected(reason: string): boolean {
    const reasons = (this.form.value.reasons || '').split(',');
    return reasons.indexOf(reason) !== -1;
  }

  isRescuer = isRescuer;

  admitPatient() {
    this.store.dispatch(
      admitPatient({
        admission: {
          hasVisitedBefore: this.form.value.hasVisitedBefore === 'Y',
          firstTimeAdmissionId: this.form.value.firstTimeAdmission || 0,
          personId: this.form.value.person || 0,
          species: this.form.value.species || '',
          reasons: (this.form.value.reasons || '')
            .split(',')
            .filter((r) => r !== ''),
          foundAt:
            this.form.value.foundAt === 'Home'
              ? AdmitPatientFoundAt.Home
              : AdmitPatientFoundAt.Elsewhere,
          foundElsewhere:
            this.form.value.foundAt === 'Home'
              ? ''
              : this.form.value.foundElsewhere || '',
          isRescue: this.form.value.isRescue || false,
          rescueName: this.form.value.rescueName || null,
          rescueNumber: this.form.value.rescueNumber || null,
          rescueLocation: this.form.value.rescueLocation || null,
          initialLocation: this.form.value.initialLocation || '',
          count:
            this.form.value.isNest === 'Y' ? this.form.value.count || 1 : 1,
        },
      }),
    );
  }

  ngOnInit() {
    this.store.dispatch(searchPeople({ text: '' }));
    this.firstTimeSubscription = timer(0, 10_000).subscribe((_) => {
      this.store.dispatch(getFirstTimePatientAdmissions());
    });
    this.formSubscription = this.form.valueChanges.subscribe((value) => {
      this.updateButtons(value);
    });
  }

  ngOnDestroy() {
    this.firstTimeSubscription?.unsubscribe();
    this.formSubscription?.unsubscribe();
  }

  updateButtons(
    value: Partial<{
      hasVisitedBefore: 'Y' | 'N' | null;
      search: string | null;
      firstTimeAdmission: number | null;
      person: number | null;
      species: string | null;
      reasons: string | null;
      foundAt: 'Home' | 'Elsewhere' | null;
      foundElsewhere: string | null;
      isRescue: boolean | null;
      rescueName: string | null;
      rescueNumber: string | null;
      rescueLocation: string | null;
      initialLocation: string | null;
      isNest: 'Y' | 'N' | null;
      count: number | null;
    }>,
  ) {
    this.sections.allowNext = false;
    this.sections.allowBack = true;

    if (this.sections.current === 'person') {
      this.sections.allowNext = this.selectedPerson !== null;
      this.sections.allowBack = false;
    } else if (this.sections.current === 'patient') {
      this.sections.allowNext = !!value.species;
    } else if (this.sections.current === 'reasons') {
      this.sections.allowNext = !!value.reasons;
    } else if (this.sections.current === 'foundAtRegular') {
      this.sections.allowNext =
        value.foundAt === 'Home' ||
        (value.foundAt === 'Elsewhere' && !!value.foundElsewhere);
    } else if (this.sections.current === 'foundAtRescue') {
      this.sections.allowNext =
        !!value.rescueName && !!value.rescueNumber && !!value.rescueLocation;
    } else if (this.sections.current === 'initialLocation') {
      this.sections.allowNext = !!value.initialLocation;
    } else if (this.sections.current === 'nest') {
      this.sections.allowNext = value.isNest === 'N' || (value.count || 1) > 1;
    } else if (this.sections.current === 'confirm') {
      this.sections.allowNext = true;
    }
  }

  next() {
    if (this.sections.current === 'person') {
      this.sections.current = 'patient';
    } else if (this.sections.current === 'patient') {
      this.sections.current = 'reasons';
    } else if (this.sections.current === 'reasons') {
      this.sections.current = this.isRescue
        ? 'foundAtRescue'
        : 'foundAtRegular';
    } else if (this.sections.current === 'foundAtRegular') {
      this.sections.current = 'initialLocation';
    } else if (this.sections.current === 'foundAtRescue') {
      this.sections.current = 'initialLocation';
    } else if (this.sections.current === 'initialLocation') {
      this.sections.current = 'nest';
    }
    this.updateButtons(this.form.value);
  }

  back() {
    if (this.sections.current === 'patient') {
      this.sections.current = 'person';
    } else if (this.sections.current === 'reasons') {
      this.sections.current = 'patient';
    } else if (this.sections.current === 'foundAtRegular') {
      this.sections.current = 'reasons';
    } else if (this.sections.current === 'foundAtRescue') {
      this.sections.current = 'reasons';
    } else if (this.sections.current === 'initialLocation') {
      this.sections.current = this.isRescue
        ? 'foundAtRescue'
        : 'foundAtRegular';
    } else if (this.sections.current === 'nest') {
      this.sections.current = 'initialLocation';
    }
    this.updateButtons(this.form.value);
  }
}
