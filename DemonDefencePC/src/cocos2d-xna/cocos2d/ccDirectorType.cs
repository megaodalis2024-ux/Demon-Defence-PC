namespace cocos2d;

public enum ccDirectorType
{
	kCCDirectorTypeNSTimer = 0,
	kCCDirectorTypeMainLoop = 1,
	kCCDirectorTypeThreadMainLoop = 2,
	kCCDirectorTypeDisplayLink = 3,
	kCCDirectorTypeDefault = kCCDirectorTypeNSTimer,
	CCDirectorTypeNSTimer = kCCDirectorTypeNSTimer,
	CCDirectorTypeMainLoop = kCCDirectorTypeMainLoop,
	CCDirectorTypeThreadMainLoop = kCCDirectorTypeThreadMainLoop,
	CCDirectorTypeDisplayLink = kCCDirectorTypeDisplayLink,
	CCDirectorTypeDefault = kCCDirectorTypeNSTimer
}
