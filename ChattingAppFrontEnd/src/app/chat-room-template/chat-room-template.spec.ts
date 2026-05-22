import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ChatRoomTemplate } from './chat-room-template';

describe('ChatRoomTemplate', () => {
  let component: ChatRoomTemplate;
  let fixture: ComponentFixture<ChatRoomTemplate>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ChatRoomTemplate],
    }).compileComponents();

    fixture = TestBed.createComponent(ChatRoomTemplate);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
