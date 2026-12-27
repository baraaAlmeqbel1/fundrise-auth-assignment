import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CampaignsManagement } from './campaigns-management';

describe('CampaignsManagement', () => {
  let component: CampaignsManagement;
  let fixture: ComponentFixture<CampaignsManagement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CampaignsManagement],
    }).compileComponents();

    fixture = TestBed.createComponent(CampaignsManagement);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
