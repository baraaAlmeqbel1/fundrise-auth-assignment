import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CompaignsDetails } from './compaignsdetails';

describe('Compaignsdetails', () => {
  let component: CompaignsDetails;
  let fixture: ComponentFixture<CompaignsDetails>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompaignsDetails],
    }).compileComponents();

    fixture = TestBed.createComponent(CompaignsDetails);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
