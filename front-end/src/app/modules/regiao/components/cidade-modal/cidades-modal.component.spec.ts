import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CidadeModalComponent } from './cidades-modal.component';

describe('CidadeModalComponent', () => {
  let component: CidadeModalComponent;
  let fixture: ComponentFixture<CidadeModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CidadeModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CidadeModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
