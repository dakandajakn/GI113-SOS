using UnityEngine;
using UnityEngine.SceneManagement;

// สคริปต์เปลี่ยนฉาก ใช้กับปุ่ม Play (หน้าเมนู) และปุ่ม Main Menu (หน้า Win / Game Over)
public class MainMenu : MonoBehaviour
{
	// ชื่อฉาก (ต้องอยู่ใน Build Settings)
	[SerializeField] string gameSceneName = "Mian game";
	[SerializeField] string menuSceneName = "SOS_MainMenu";

	// ผูกกับ OnClick ของปุ่ม Play
	public void PlayGame()
	{
		SceneManager.LoadScene(gameSceneName);
	}

	// ผูกกับ OnClick ของปุ่ม Main Menu
	public void GoToMainMenu()
	{
		Time.timeScale = 1f; // ตอนแพ้/ชนะ เกมถูกหยุดไว้ (timeScale = 0) ต้องคืนค่าก่อน
		SceneManager.LoadScene(menuSceneName);
	}
}
