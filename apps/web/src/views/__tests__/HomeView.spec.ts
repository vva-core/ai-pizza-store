import { describe, expect, it } from 'vitest'
import { mount } from '@vue/test-utils'
import HomeView from '../HomeView.vue'

describe('HomeView', () => {
  it('renders the store title', () => {
    const wrapper = mount(HomeView)
    expect(wrapper.text()).toContain('Pizza Store')
  })
})
